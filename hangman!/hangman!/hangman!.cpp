#include <iostream> // библиотека выхода/входа
#include <fstream>
#include <windows.h> // библиотека для паузы на экране
#include <ctime>
#include <vector>
using namespace std;


class Hangman {
protected:


    short a;
    int i1;
    int counter;
    int i2;
    int p1;
    int p2;
    int vpoint;
    friend class Ui;
    friend class Game;
public:
    Hangman() {
        a = 0;
        i1 = 0;
        counter = 0;
        i2 = 0;
        p1 = 0;
        p2 = 0;
        vpoint = 0;
    }

    ~Hangman() {


    }
};
class Game : public Hangman {
    friend class Ui;
public:

    void hangmangame() {
        char word[100];
        int start, end;
        start = 0;
        end = 0;
        int iWord = 0;
        ifstream file("word.txt");
        if (!file.is_open()) {
            cout << "File is not a real";
            return;
        }







        file.getline(word, 100);
        for (int i = 0; i < strlen(word); i++) {
            if (word[i] == ' ') {
                iWord++;
            }
        }
        int random = rand() % iWord + 0;
        for (int i = 0; i < strlen(word); i++) {
            if (word[i] == ' ') {
                start++;
            }
            if (start == random) {
                start = i;
                break;
            }
        }
        for (int i = start + 1; i < strlen(word); i++) {
            if (word[i] == ' ') {
                end = i;
                break;
            }
        }
        char* word1 = new char[end - start];
        for (int i = 0; i < end - start; i++) {
            word1[i] = ' ';
        }

        for (int i = start + 1; i < end; i++) {
            word1[i] = word[i];
        }



        for (int i = start; i < end; i++) {
            a++;
        }


        char* word2 = new char[a];
        for (int i = 0; i < a; i++) {
            word2[i] = ' ';
        }
        for (int i = start + 1; i < end; i++) {
            word2[i - start] = word1[i];
        }



        for (int i = 0; i < a; i++) {
            if (word2[i] == 'Z') word2[i] = 'A';
            else word2[i]--;
        }


        file.close();

        char buffer[100]; // буффер использованных букв
        int buffer_i = 0;
        char* ar = new char[a];
        int countTryes = 0;
        for (int i = 1; i < a; i++) {
            ar[i] = ' ';
            cout << "[" << ar[i] << "] ";
        }
        // проверка буквы на не символ и не на цифру по таблице ASCII
        vector<char> letters;
        clock_t t0 = clock();
        do {




            char letter;
            cout << endl << "Enter letter" << endl;
            cin >> letter;
            do {
                if (letter < 97 || letter > 122) {
                    cout << "You entered an invalid character, please try again" << endl;
                    cin >> letter;
                }
            } while (letter < 97 || letter > 122);
            // цикл отвечающий за проверку буквы на наличие в буфере, и последующая ее запись


            letters.push_back(letter);
            countTryes++;
            for (int i = 0; i < a; i++) {
                if (letter == word2[i]) {
                    buffer_i++;
                    for (int i5 = 0; i5 < buffer_i; i5++) {
                        buffer[i5] = letter;
                        if (buffer[i5] == ar[i]) {
                            ++i2;
                            for (int i = 0; i < a; i++) {
                                if (buffer[i5] == ar[i]) {
                                    i1--;
                                }
                            }
                            cout << "This letter has been used, try again, number of errors" << i2 << " Out of 6" << endl;
                            break;
                        }
                        break;
                    }
                    // счетчик отгаданных букв
                    for (int i = 0; i < a; i++) {
                        if (word2[i] == letter) {
                            ar[i] = word2[i];
                            i1++;

                        }
                    }
                    // вывод слова
                    for (int i = 0; i < a; i++) {
                        cout << "[" << ar[i] << "] ";

                    }
                    break;
                }
                // если буква неверная
                else
                {
                    if (letter != word2[i] && i == a - 1) {
                        cout << "You entered an invalid letter, error count =  " << i2 + 1 << "  Out of 6";
                        i2++;
                    }
                }
            }
            // цикл работает пока счетчик не насчитает количество отгаданных букв, переменная А отвечает за количество букв в слове
        } while (i1 < a - 1 && i2 <= 5);
        if (i1 >= a - 1) {
            cout << endl << "Victory!" << endl;
            cout << "Word = ";
            for (int i = 1; i < a; i++) {
                cout << word2[i];
            }
            cout << endl << "Letters = ";
            for (int i = 0; i < letters.size(); i++) {
                cout << letters[i] << " ";
            }
            cout << endl << "Count tryes = " << countTryes << endl;

            clock_t t1 = clock();
            cout << "time: " << (double)(t1 - t0) / CLOCKS_PER_SEC << endl;
        }
        if (i2 >= 5) {
            cout << endl << "Defeat" << endl;
            cout << "Word = ";
            for (int i = 1; i < a; i++) {
                cout << word2[i];
            }
            cout << endl << "Letters = ";
            for (int i = 0; i < letters.size(); i++) {
                cout << letters[i] << " ";
            }
            cout << endl << "Count tryes = " << countTryes << endl;

            clock_t t1 = clock();
            cout << "time: " << (double)(t1 - t0) / CLOCKS_PER_SEC << endl;
        }
    }
};

class Ui : public Hangman, public Game {
public:
    void UI() {
        short stop = 0;
        int a;
        do {
            cout << endl << "Welcome to the game 'Hangman'" << endl << "Press '1' to start game " << "Exit from the game, press 4." << endl;
            cin >> a;
            do {
                if (a <= 0 || a > 4) {
                    cout << "You entered an invalid number, please try again 1";
                    cin >> a;
                }
            } while (a <= 0 || a > 4);
            if (a == 1) {



                hangmangame();
                stop++;
            }



            if (a == 4) {
                return;
            }

        } while (stop == 0);
    }
};

int main() {
    srand(time(0));
    Ui game;
    game.UI();
    system("pause");
}
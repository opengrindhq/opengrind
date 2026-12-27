#include <algorithm>
#include <vector>
using namespace std;

class ATM {
    const int values[5] = {20, 50, 100, 200, 500};
    vector<long long> notes = vector<long long>(5, 0);  // notes held of each value

public:
    ATM() {}

    void deposit(vector<int>& banknotesCount) {
        for (int i = 0; i < 5; i++) notes[i] += banknotesCount[i];
    }

    vector<int> withdraw(int amount) {
        vector<int> taken(5, 0);
        long long due = amount;
        for (int i = 4; i >= 0; i--) {
            long long value = values[i];
            long long held = notes[i];
            long long fit = due / value;  // how many notes of this value the amount still owed has room for
            long long use = min(held, fit);
            taken[i] = (int)use;
            due -= use * value;
        }
        if (due > 0) return {-1};
        for (int j = 0; j < 5; j++) notes[j] -= taken[j];
        return taken;
    }
};

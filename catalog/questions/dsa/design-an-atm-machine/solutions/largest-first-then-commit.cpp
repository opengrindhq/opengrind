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
            long long use = min(notes[i], due / values[i]);
            taken[i] = (int)use;
            due -= use * values[i];
        }
        if (due > 0) return {-1};
        for (int i = 0; i < 5; i++) notes[i] -= taken[i];
        return taken;
    }
};

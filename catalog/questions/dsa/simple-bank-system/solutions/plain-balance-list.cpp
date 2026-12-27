#include <vector>
using namespace std;

class Bank {
    vector<long long> balance;

    bool exists(int account) const {
        return account >= 1 && account <= (int)balance.size();
    }

public:
    Bank(vector<long long>& balance) : balance(balance) {}

    bool transfer(int account1, int account2, long long money) {
        if (!exists(account1) || !exists(account2)) return false;
        // Account numbers start at 1 and list positions at 0.
        int source = account1 - 1;
        int target = account2 - 1;
        if (balance[source] < money) return false;
        // Every check has passed, so both changes can be made.
        balance[source] -= money;
        balance[target] += money;
        return true;
    }

    bool deposit(int account, long long money) {
        if (!exists(account)) return false;
        int index = account - 1;
        balance[index] += money;
        return true;
    }

    bool withdraw(int account, long long money) {
        if (!exists(account)) return false;
        int index = account - 1;
        if (balance[index] < money) return false;
        balance[index] -= money;
        return true;
    }
};

#include <functional>
#include <queue>
#include <vector>
using namespace std;

class Solution {
public:
    int maxTransactions(vector<int>& amounts) {
        priority_queue<int, vector<int>, greater<int>> debits;
        long long balance = 0;
        int kept = 0;
        for (int amount : amounts) {
            balance += amount;
            kept++;
            if (amount < 0) debits.push(amount);
            if (balance < 0) {
                balance -= debits.top();
                debits.pop();
                kept--;
            }
        }
        return kept;
    }
};

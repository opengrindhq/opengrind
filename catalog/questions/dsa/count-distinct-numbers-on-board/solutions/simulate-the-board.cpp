#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int distinctIntegers(int n) {
        unordered_set<int> board = {n};
        vector<int> pending = {n};
        while (!pending.empty()) {
            int x = pending.back();
            pending.pop_back();
            vector<int> remainders;
            for (int i = 1; i <= n; i++) remainders.push_back(x % i);
            vector<int> added;
            for (int i = 1; i <= n; i++) {
                if (remainders[i - 1] == 1 && board.count(i) == 0) added.push_back(i);
            }
            for (int i : added) {
                board.insert(i);
                pending.push_back(i);
            }
        }
        return (int)board.size();
    }
};

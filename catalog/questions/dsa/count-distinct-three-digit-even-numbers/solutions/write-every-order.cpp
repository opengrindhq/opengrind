#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int totalNumbers(vector<int>& digits) {
        int n = digits.size();
        unordered_set<int> found;
        for (int i = 0; i < n; i++) {
            for (int j = 0; j < n; j++) {
                for (int k = 0; k < n; k++) {
                    if (i == j || i == k || j == k) {
                        continue;  // each entry is used at most once
                    }
                    int first = digits[i], middle = digits[j], last = digits[k];
                    int number = 100 * first + 10 * middle + last;
                    if (first != 0 && last % 2 == 0) {
                        found.insert(number);  // a set keeps a repeated number once
                    }
                }
            }
        }
        return found.size();
    }
};

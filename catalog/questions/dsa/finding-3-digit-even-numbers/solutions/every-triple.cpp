#include <set>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> findEvenNumbers(vector<int>& digits) {
        int n = digits.size();
        set<int> found;  // drops repeats and stays in ascending order
        for (int i = 0; i < n; i++) {
            for (int j = 0; j < n; j++) {
                for (int k = 0; k < n; k++) {
                    if (i == j || j == k || i == k) continue;  // one position can't fill two places
                    int number = 100 * digits[i] + 10 * digits[j] + digits[k];
                    if (number >= 100 && number % 2 == 0) found.insert(number);
                }
            }
        }
        return vector<int>(found.begin(), found.end());
    }
};

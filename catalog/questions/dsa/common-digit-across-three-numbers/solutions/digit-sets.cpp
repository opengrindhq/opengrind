#include <set>
#include <string>
using namespace std;

class Solution {
public:
    int commonDigit(int a, int b, int c) {
        set<int> shared = {0, 1, 2, 3, 4, 5, 6, 7, 8, 9}; // before reading anything, any digit could be the one
        for (int number : {a, b, c}) {
            set<int> digits;
            for (char ch : to_string(number)) digits.insert(ch - '0');
            set<int> kept;
            for (int digit : shared) {
                if (digits.count(digit)) kept.insert(digit); // drop every digit this number lacks
            }
            shared = kept;
        }
        if (shared.empty()) return -1;
        return *shared.begin();
    }
};

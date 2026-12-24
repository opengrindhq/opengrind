#include <string>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    bool isHappy(int n) {
        unordered_set<int> seen;
        while (n != 1 && !seen.count(n)) {
            seen.insert(n);
            int value = n;
            vector<int> squares;
            for (char d : to_string(value)) squares.push_back((d - '0') * (d - '0'));
            n = 0;
            for (int square : squares) n += square;
        }
        return n == 1;
    }
};

#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int minPartitions(string n) {
        vector<int> digits;
        for (char c : n) digits.push_back(c - '0');
        int rounds = 0;
        while (any_of(digits.begin(), digits.end(), [](int d) { return d > 0; })) {
            vector<int> piece;
            for (int d : digits) piece.push_back(d > 0 ? 1 : 0);
            for (size_t i = 0; i < digits.size(); i++) digits[i] -= piece[i];
            rounds++;
        }
        return rounds;
    }
};

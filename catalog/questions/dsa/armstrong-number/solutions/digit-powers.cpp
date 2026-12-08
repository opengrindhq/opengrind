#include <string>
using namespace std;

class Solution {
public:
    bool isArmstrong(int num) {
        string digits = to_string(num);
        int k = digits.size();
        long long total = 0;
        for (char c : digits) {
            long long power = 1;
            for (int i = 0; i < k; i++) power *= c - '0';
            total += power;
        }
        return total == num;
    }
};

#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int sumOfEncryptedInt(vector<int>& nums) {
        int total = 0;
        for (int x : nums) {
            string digits = to_string(x);
            char largest = '0';
            for (char c : digits) {
                if (c > largest) {
                    largest = c;
                }
            }
            string encrypted = "";
            for (size_t i = 0; i < digits.size(); i++) {
                encrypted += largest;
            }
            total += stoi(encrypted);
        }
        return total;
    }
};

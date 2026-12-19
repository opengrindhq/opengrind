#include <algorithm>
#include <bitset>
#include <string>

class Solution {
public:
    int hammingWeight(int n) {
        std::string binary = std::bitset<32>(n).to_string();
        return std::count(binary.begin(), binary.end(), '1');
    }
};

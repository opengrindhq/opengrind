#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> firstLast(string s, char c) {
        vector<int> positions;
        int index = -1;
        for (size_t i = 0; i < s.size(); i++) {
            unsigned char b = s[i];
            if ((b & 0xC0) == 0x80) continue; // continuation byte of a multi-byte character
            index++;
            if (s[i] == c) positions.push_back(index);
        }
        if (positions.empty()) return {};
        return {positions.front(), positions.back()};
    }
};

#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<char> compress(vector<char>& chars) {
        vector<char> out;
        size_t i = 0;
        while (i < chars.size()) {
            size_t j = i;
            while (j < chars.size() && chars[j] == chars[i]) j++;
            out.push_back(chars[i]);
            if (j - i > 1) {
                for (char digit : to_string(j - i)) out.push_back(digit);
            }
            i = j;
        }
        return out;
    }
};

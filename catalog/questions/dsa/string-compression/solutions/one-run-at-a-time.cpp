#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<char> compress(vector<char>& chars) {
        vector<char> out;
        size_t start = 0;
        while (start < chars.size()) {
            char ch = chars[start];
            size_t end = start;
            while (end < chars.size() && chars[end] == ch) end++;
            size_t length = end - start;
            out.push_back(ch);
            if (length > 1) {
                for (char digit : to_string(length)) out.push_back(digit);
            }
            start = end;
        }
        return out;
    }
};

#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> charCounts(string s) {
        string ordered = s;
        sort(ordered.begin(), ordered.end());  // every character of s, lowest code first
        vector<string> out;
        int start = 0;
        while (start < (int)ordered.size()) {
            char c = ordered[start];
            int end = start;
            while (end < (int)ordered.size() && ordered[end] == c) end++;
            int length = end - start;
            if (c != ' ') out.push_back(string(1, c) + " " + to_string(length));
            start = end;
        }
        return out;
    }
};

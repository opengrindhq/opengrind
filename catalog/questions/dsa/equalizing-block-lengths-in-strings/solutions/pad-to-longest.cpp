#include <string>
#include <vector>
#include <algorithm>
using namespace std;

class Solution {
public:
    int minAdditions(string s) {
        vector<int> lengths;
        size_t i = 0;
        while (i < s.size()) {
            size_t j = i;
            while (j < s.size() && s[j] == s[i]) j++;
            lengths.push_back((int)(j - i));
            i = j;
        }
        int longest = *max_element(lengths.begin(), lengths.end());
        int total = 0;
        for (int length : lengths) {
            int gap = longest - length;
            total += gap;
        }
        return total;
    }
};

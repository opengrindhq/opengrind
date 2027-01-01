#include <cstdlib>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int countCompleteSubstrings(string word, int k) {
        int n = word.size();
        int total = 0;
        for (int start = 0; start < n; start++) {
            int counts[26] = {0};
            vector<int> ends;  // where the complete substrings that begin at start end
            for (int end = start; end < n; end++) {
                if (end > start) {
                    int gap = abs(word[end] - word[end - 1]);
                    if (gap > 2) {
                        break;
                    }
                }
                counts[word[end] - 'a']++;
                bool complete = true;
                for (int v : counts) {
                    if (v != 0 && v != k) {
                        complete = false;
                    }
                }
                if (complete) {
                    ends.push_back(end);
                }
            }
            total += ends.size();
        }
        return total;
    }
};

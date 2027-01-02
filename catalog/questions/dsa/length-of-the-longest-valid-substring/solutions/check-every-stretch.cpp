#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
    bool isValid(const string& stretch, const vector<string>& forbidden) {
        for (const string& piece : forbidden) {
            if (stretch.find(piece) != string::npos) return false;
        }
        return true;
    }

public:
    int longestValidSubstring(string word, vector<string>& forbidden) {
        int n = word.size();
        int best = 0;
        for (int start = 0; start < n; start++) {
            int stop = start;
            // Once a forbidden string fits, every longer stretch from this start contains it too.
            while (stop < n && isValid(word.substr(start, stop - start + 1), forbidden)) {
                stop++;
            }
            int length = stop - start;
            best = max(best, length);
        }
        return best;
    }
};

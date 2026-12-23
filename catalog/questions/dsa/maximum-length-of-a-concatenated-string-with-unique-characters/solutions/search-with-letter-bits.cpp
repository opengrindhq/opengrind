#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int maxLength(vector<string>& arr) {
        // Keep the words that repeat no letter, each with its letters as one flag per bit.
        words.clear();
        flags.clear();
        for (const string& w : arr) {
            int bits = 0;
            bool ok = true;
            for (char ch : w) {
                int bit = 1 << (ch - 'a');
                if (bits & bit) {
                    ok = false;
                    break;
                }
                bits |= bit;
            }
            if (ok) {
                words.push_back(w);
                flags.push_back(bits);
            }
        }
        best = 0;
        search(0, 0, 0);
        return best;
    }

private:
    vector<string> words;
    vector<int> flags;
    int best = 0;

    void search(int start, int used, int total) {
        best = max(best, total);
        for (int j = start; j < (int)words.size(); j++) {
            int bits = flags[j];
            int length = words[j].size();
            int joined = total + length;
            int clash = used & bits;  // the letters this word shares with the words taken
            if (clash == 0) search(j + 1, used | bits, joined);
        }
    }
};

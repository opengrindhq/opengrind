#include <algorithm>
#include <set>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string removeDuplicateLetters(const string& s) {
        set<char> letters(s.begin(), s.end());
        string candidate(letters.begin(), letters.end());
        do {
            string found;       // the start of the candidate that we have met so far, in order
            vector<int> spots;  // where in s each of those letters stands
            for (int i = 0; i < (int)s.size(); i++) {
                if (found.size() < candidate.size() && s[i] == candidate[found.size()]) {
                    found.push_back(s[i]);
                    spots.push_back(i);
                }
            }
            if (found == candidate) {
                return candidate;
            }
        } while (next_permutation(candidate.begin(), candidate.end()));
        return "";
    }
};

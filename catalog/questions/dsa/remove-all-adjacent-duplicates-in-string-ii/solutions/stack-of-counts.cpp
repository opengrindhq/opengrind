#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string removeDuplicates(string s, int k) {
        vector<char> letters;
        vector<int> counts;
        for (char ch : s) {
            if (!letters.empty() && letters.back() == ch) {
                counts.back()++;
                if (counts.back() == k) {
                    letters.pop_back();
                    counts.pop_back();
                }
            } else {
                letters.push_back(ch);
                counts.push_back(1);
            }
        }
        string out;
        for (size_t i = 0; i < letters.size(); i++) {
            out.append(counts[i], letters[i]);
        }
        return out;
    }
};

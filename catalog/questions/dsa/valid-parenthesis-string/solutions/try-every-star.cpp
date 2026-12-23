#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    bool checkValidString(string s) {
        int stars = count(s.begin(), s.end(), '*');
        string picks(stars, '(');  // picks[k] is how the k-th star is read; a space is nothing
        while (true) {
            int k = 0;
            int depth = 0;
            vector<int> depths;  // how many brackets are open after each character
            bool balanced = true;
            for (char ch : s) {
                if (ch == '*') {
                    ch = picks[k];
                    k++;
                }
                if (ch == '(') {
                    depth++;
                } else if (ch == ')') {
                    depth--;
                }
                depths.push_back(depth);
                if (depth < 0) {  // a close bracket with nothing to close
                    balanced = false;
                    break;
                }
            }
            if (balanced && depth == 0) {
                return true;
            }
            // The next combination: change the last star that has a reading left, and restart those after it.
            int last = stars - 1;
            while (last >= 0 && picks[last] == ' ') {
                picks[last] = '(';
                last--;
            }
            if (last < 0) {
                return false;
            }
            picks[last] = picks[last] == '(' ? ')' : ' ';
        }
    }
};

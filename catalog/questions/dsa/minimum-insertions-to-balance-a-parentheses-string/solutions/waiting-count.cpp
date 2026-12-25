#include <string>
using namespace std;

class Solution {
public:
    int minInsertions(string s) {
        int n = s.size();
        int insertions = 0;
        int opens = 0;  // opening brackets still waiting for their pair
        int i = 0;
        while (i < n) {
            int cost = 0;  // insertions this piece needs
            if (s[i] == '(') {
                opens++;
                i++;
            } else if (i + 1 < n && s[i + 1] == ')') {
                // A full pair: it closes a waiting bracket, or needs one inserted in front.
                if (opens > 0) opens--;
                else cost = 1;
                i += 2;
            } else {
                // A lone closing bracket: one insertion completes it if a bracket is waiting,
                // otherwise it needs an opening bracket and a closing bracket.
                if (opens > 0) {
                    opens--;
                    cost = 1;
                } else {
                    cost = 2;
                }
                i++;
            }
            insertions += cost;
        }
        return insertions + 2 * opens;
    }
};

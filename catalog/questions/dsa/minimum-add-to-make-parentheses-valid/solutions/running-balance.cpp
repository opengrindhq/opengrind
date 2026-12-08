#include <string>
using namespace std;

class Solution {
public:
    int minAddToMakeValid(string s) {
        int waiting = 0;   // opening brackets still waiting for a closing partner
        int inserted = 0;  // closing brackets that found nothing waiting
        for (char ch : s) {
            if (ch == '(') {
                waiting++;
            } else if (waiting > 0) {
                waiting--;
            } else {
                inserted++;
            }
        }
        return inserted + waiting;
    }
};

#include <string>
using namespace std;

class Solution {
public:
    string smallestString(string s) {
        string best;
        int n = s.size();
        for (int start = 0; start < n; start++) {
            string here;  // the smallest string from a run that starts here
            for (int stop = start; stop < n; stop++) {
                string candidate = s;
                for (int k = start; k <= stop; k++) {
                    candidate[k] = s[k] == 'a' ? 'z' : s[k] - 1;
                }
                if (here.empty() || candidate < here) here = candidate;
            }
            if (best.empty() || here < best) best = here;
        }
        return best;
    }
};

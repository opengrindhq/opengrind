#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int numOfStrings(vector<string>& patterns, string word) {
        int count = 0;
        for (const string& p : patterns) {
            int m = (int)p.size();
            int last = (int)word.size() - m;  // the last start where p fits
            for (int start = 0; start <= last; start++) {
                string window = word.substr(start, m);
                if (window == p) {
                    count++;
                    break;
                }
            }
        }
        return count;
    }
};

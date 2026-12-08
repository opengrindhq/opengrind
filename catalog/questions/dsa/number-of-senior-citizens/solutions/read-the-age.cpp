#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int countSeniors(vector<string>& details) {
        int count = 0;
        for (const string& d : details) {
            // Positions 11 and 12 hold the two-digit age.
            int age = stoi(d.substr(11, 2));
            if (age > 60) count++;
        }
        return count;
    }
};

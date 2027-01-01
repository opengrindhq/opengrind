#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> averageMarks(vector<char>& initials, vector<vector<int>>& marks) {
        vector<string> out;
        for (size_t i = 0; i < initials.size(); i++) {
            int total = marks[i][0] + marks[i][1] + marks[i][2];
            int left = total;
            int whole = 0;
            while (left >= 3) {
                left -= 3;  // One point for each of the three shares.
                whole++;
            }
            out.push_back(string(1, initials[i]) + " " + to_string(whole));
        }
        return out;
    }
};

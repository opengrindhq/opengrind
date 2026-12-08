#include <algorithm>
#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    int minMovesToSeat(vector<int>& seats, vector<int>& students) {
        vector<int> s = seats;
        vector<int> t = students;
        sort(s.begin(), s.end());
        sort(t.begin(), t.end());
        int moves = 0;
        for (size_t i = 0; i < s.size(); i++) {
            moves += abs(s[i] - t[i]);
        }
        return moves;
    }
};

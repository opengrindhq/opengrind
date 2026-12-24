#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> findAllPeople(int n, vector<vector<int>>& meetings, int firstPerson) {
        vector<bool> knows(n, false);
        knows[0] = true;
        knows[firstPerson] = true;
        sort(meetings.begin(), meetings.end(),
             [](const vector<int>& a, const vector<int>& b) { return a[2] < b[2]; });
        size_t start = 0;
        while (start < meetings.size()) {
            int moment = meetings[start][2];
            size_t end = start;
            while (end < meetings.size() && meetings[end][2] == moment) {
                end++;
            }
            // Keep sweeping this moment's meetings until one full sweep passes the secret on nowhere.
            bool changed = true;
            while (changed) {
                changed = false;
                for (size_t i = start; i < end; i++) {
                    int x = meetings[i][0], y = meetings[i][1];
                    if (knows[x] != knows[y]) {
                        knows[x] = true;
                        knows[y] = true;
                        changed = true;
                    }
                }
            }
            start = end;
        }
        vector<int> result;
        for (int person = 0; person < n; person++) {
            if (knows[person]) {
                result.push_back(person);
            }
        }
        return result;
    }
};

#include <map>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> prisonAfterNDays(vector<int>& cells, int n) {
        vector<int> state = cells;
        map<vector<int>, int> seen;
        int day = 0;
        while (day < n) {
            auto it = seen.find(state);
            if (it != seen.end()) {
                // This row already appeared on day `first`, so the rows repeat every `period` days.
                int first = it->second;
                int period = day - first;
                int daysLeft = n - day;
                int remaining = daysLeft % period;
                for (int i = 0; i < remaining; i++) {
                    state = step(state);
                    day++;
                }
                // Day n is some whole loops after this day, so it has the same row.
                return state;
            }
            seen[state] = day;
            state = step(state);
            day++;
        }
        return state;
    }

private:
    vector<int> step(const vector<int>& s) {
        vector<int> next(s.size(), 0);
        for (size_t i = 1; i + 1 < s.size(); i++) next[i] = (s[i - 1] == s[i + 1]) ? 1 : 0;
        return next;
    }
};

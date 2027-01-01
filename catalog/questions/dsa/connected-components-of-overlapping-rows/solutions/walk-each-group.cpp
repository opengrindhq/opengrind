#include <algorithm>
#include <queue>
#include <vector>
using namespace std;

class Solution {
public:
    int numberOfComponents(vector<vector<int>>& properties, int k) {
        int n = properties.size();
        vector<int> groupOf(n, 0);  // 0 means no walk has reached the row yet
        int groups = 0;
        for (int start = 0; start < n; start++) {
            if (groupOf[start] != 0) continue;
            groups++;
            groupOf[start] = groups;
            queue<int> waiting;
            waiting.push(start);
            while (!waiting.empty()) {
                int row = waiting.front();
                waiting.pop();
                vector<int> found;  // the new rows this row leads to
                for (int other = 0; other < n; other++) {
                    if (groupOf[other] != 0) continue;
                    vector<int> shared;
                    for (int value : properties[row]) {
                        // A repeat of a value already in shared counts once.
                        if (holds(properties[other], value) && !holds(shared, value)) {
                            shared.push_back(value);
                        }
                    }
                    if ((int)shared.size() >= k) {
                        groupOf[other] = groups;
                        found.push_back(other);
                    }
                }
                for (int other : found) waiting.push(other);
            }
        }
        return groups;
    }

private:
    static bool holds(const vector<int>& row, int value) {
        return find(row.begin(), row.end(), value) != row.end();
    }
};

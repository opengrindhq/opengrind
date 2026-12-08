#include <algorithm>
#include <map>
#include <set>
#include <sstream>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> invalidTransactions(vector<string>& transactions) {
        struct Row {
            string name;
            int time;
            int amount;
            string city;
            int idx;
        };
        vector<Row> rows;
        for (int idx = 0; idx < (int)transactions.size(); idx++) {
            stringstream ss(transactions[idx]);
            string name, time, amount, city;
            getline(ss, name, ',');
            getline(ss, time, ',');
            getline(ss, amount, ',');
            getline(ss, city, ',');
            rows.push_back({name, stoi(time), stoi(amount), city, idx});
        }

        set<int> flagged;
        map<string, vector<Row>> groups;
        for (const Row& r : rows) {
            if (r.amount > 1000) {
                flagged.insert(r.idx);
            }
            groups[r.name].push_back(r);
        }

        for (auto& entry : groups) {
            vector<Row>& group = entry.second;
            sort(group.begin(), group.end(), [](const Row& a, const Row& b) { return a.time < b.time; });
            int n = group.size();
            map<string, int> cityCount;
            int lo = 0, hi = 0;
            for (const Row& r : group) {
                while (hi < n && group[hi].time <= r.time + 60) {
                    cityCount[group[hi].city]++;
                    hi++;
                }
                while (group[lo].time < r.time - 60) {
                    cityCount[group[lo].city]--;
                    lo++;
                }
                if ((hi - lo) - cityCount[r.city] > 0) {
                    flagged.insert(r.idx);
                }
            }
        }

        vector<string> out;
        for (int idx : flagged) {
            out.push_back(transactions[idx]);
        }
        return out;
    }
};

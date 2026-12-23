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
        map<string, vector<Row>> byName;
        for (const Row& row : rows) {
            if (row.amount > 1000) {
                flagged.insert(row.idx);
            }
            byName[row.name].push_back(row);
        }

        for (auto& entry : byName) {
            vector<Row>& group = entry.second;
            sort(group.begin(), group.end(), [](const Row& a, const Row& b) { return a.time < b.time; });
            int n = group.size();
            map<string, int> cityCount;
            int lo = 0, hi = 0;
            for (const Row& record : group) {
                int earliest = record.time - 60, latest = record.time + 60;
                while (hi < n && group[hi].time <= latest) {
                    cityCount[group[hi].city]++;
                    hi++;
                }
                while (group[lo].time < earliest) {
                    cityCount[group[lo].city]--;
                    lo++;
                }
                int inWindow = hi - lo;
                int sameCity = cityCount[record.city];
                int others = inWindow - sameCity;
                if (others > 0) {
                    flagged.insert(record.idx);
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

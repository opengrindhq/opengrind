#include <cstdlib>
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
        };
        vector<Row> rows;
        for (const string& text : transactions) {
            stringstream parts(text);
            string name, time, amount, city;
            getline(parts, name, ',');
            getline(parts, time, ',');
            getline(parts, amount, ',');
            getline(parts, city, ',');
            rows.push_back({name, stoi(time), stoi(amount), city});
        }

        vector<string> out;
        int n = rows.size();
        for (int i = 0; i < n; i++) {
            bool bad = rows[i].amount > 1000;
            for (int j = 0; j < n; j++) {
                if (j == i) {
                    continue;
                }
                int gap = abs(rows[j].time - rows[i].time);
                bool clash = rows[j].name == rows[i].name && rows[j].city != rows[i].city && gap <= 60;
                if (clash) {
                    bad = true;
                    break;
                }
            }
            if (bad) {
                out.push_back(transactions[i]);
            }
        }
        return out;
    }
};

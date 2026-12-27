#include <map>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> reconcile(vector<string>& start, vector<string>& transactions, vector<string>& ending) {
        // An ordered map keeps its names sorted, so the report needs no sort of its own.
        map<string, long long> diff;
        auto apply = [&diff](const string& record, long long sign) {
            size_t colon = record.find(':');
            string name = record.substr(0, colon);
            long long before = diff[name];
            long long change = sign * stoll(record.substr(colon + 1));
            long long total = before + change;
            diff[name] = total;
        };
        for (const string& record : start) apply(record, 1);
        for (const string& record : transactions) apply(record, 1);
        // A final count is what the stock should hold, so it is taken away.
        for (const string& record : ending) apply(record, -1);
        vector<string> report;
        for (const auto& [stock, total] : diff) {
            if (total != 0) report.push_back(stock + ":" + to_string(total));
        }
        return report;
    }
};

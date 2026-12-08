#include <map>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> reconcile(vector<string>& start, vector<string>& transactions, vector<string>& ending) {
        map<string, long long> diff;
        auto apply = [&diff](const string& record, long long sign) {
            size_t colon = record.find(':');
            diff[record.substr(0, colon)] += sign * stoll(record.substr(colon + 1));
        };
        for (const string& record : start) apply(record, 1);
        for (const string& record : transactions) apply(record, 1);
        for (const string& record : ending) apply(record, -1);
        vector<string> report;
        for (const auto& entry : diff) {
            if (entry.second != 0) report.push_back(entry.first + ":" + to_string(entry.second));
        }
        return report;
    }
};

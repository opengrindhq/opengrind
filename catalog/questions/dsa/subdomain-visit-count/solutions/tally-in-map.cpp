#include <string>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> subdomainVisits(vector<string>& cpdomains) {
        unordered_map<string, int> totals;
        for (const string& record : cpdomains) {
            size_t space = record.find(' ');
            int count = stoi(record.substr(0, space));
            string domain = record.substr(space + 1);
            vector<size_t> starts = {0};
            for (size_t i = 0; i < domain.size(); i++) {
                if (domain[i] == '.') starts.push_back(i + 1);
            }
            for (size_t start : starts) {
                string name = domain.substr(start);
                int before = totals[name];  // 0 for a new name
                totals[name] = before + count;
            }
        }
        vector<string> out;
        for (const auto& entry : totals) {
            out.push_back(to_string(entry.second) + " " + entry.first);
        }
        return out;
    }
};

#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> subdomainVisits(vector<string>& cpdomains) {
        vector<string> names;  // in the order they first appear
        vector<int> totals;    // totals[place] belongs to names[place]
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
                size_t place = 0;
                while (place < names.size() && names[place] != name) place++;
                if (place == names.size()) {
                    names.push_back(name);
                    totals.push_back(0);
                }
                int before = totals[place];
                totals[place] = before + count;
            }
        }
        vector<string> out;
        for (size_t place = 0; place < names.size(); place++) {
            out.push_back(to_string(totals[place]) + " " + names[place]);
        }
        return out;
    }
};

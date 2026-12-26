#include <algorithm>
#include <sstream>
#include <string>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> parseAcceptLanguage(string header) {
        vector<pair<double, string>> entries;
        stringstream ss(header);
        string part;
        while (getline(ss, part, ',')) {
            size_t first = part.find_first_not_of(' ');
            size_t last = part.find_last_not_of(' ');
            part = part.substr(first, last - first + 1);
            size_t semi = part.find(';');
            string tag = part.substr(0, semi);
            double weight = 1.0;  // no weight written means 1
            if (semi != string::npos) {
                weight = stod(part.substr(semi + 3));
            }
            if (weight > 0) {
                entries.push_back({weight, tag});
            }
        }
        // Entries with equal weights keep their header order; plain sort does not promise that.
        stable_sort(entries.begin(), entries.end(),
                    [](const pair<double, string>& x, const pair<double, string>& y) {
                        return x.first > y.first;
                    });
        vector<string> out;
        for (auto& e : entries) {
            out.push_back(e.second);
        }
        return out;
    }
};

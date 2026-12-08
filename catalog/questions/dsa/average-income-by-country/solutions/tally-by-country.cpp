#include <map>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> averageIncomeByCountry(vector<string>& countries, vector<int>& incomes) {
        map<string, long long> totals, counts;
        for (size_t i = 0; i < countries.size(); i++) {
            totals[countries[i]] += incomes[i];
            counts[countries[i]] += 1;
        }
        vector<string> out;
        for (auto &entry : totals) {
            out.push_back(entry.first + "=" + to_string(entry.second / counts[entry.first]));
        }
        return out;
    }
};

#include <algorithm>
#include <string>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> averageIncomeByCountry(vector<string>& countries, vector<int>& incomes) {
        unordered_map<string, long long> totals, counts;
        for (size_t i = 0; i < countries.size(); i++) {
            totals[countries[i]] += incomes[i];
            counts[countries[i]] += 1;
        }
        vector<string> names;
        for (auto& entry : totals) names.push_back(entry.first);
        sort(names.begin(), names.end());
        vector<string> answer;
        for (const string& name : names) {
            long long average = totals[name] / counts[name];
            answer.push_back(name + "=" + to_string(average));
        }
        return answer;
    }
};

#include <set>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> averageIncomeByCountry(vector<string>& countries, vector<int>& incomes) {
        set<string> names(countries.begin(), countries.end());
        vector<string> answer;
        for (const string& name : names) {
            long long total = 0;
            long long count = 0;
            for (size_t i = 0; i < countries.size(); i++) {
                if (countries[i] == name) {
                    total += incomes[i];
                    count += 1;
                }
            }
            long long average = total / count;
            answer.push_back(name + "=" + to_string(average));
        }
        return answer;
    }
};

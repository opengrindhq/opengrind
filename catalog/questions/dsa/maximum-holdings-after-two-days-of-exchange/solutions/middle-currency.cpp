#include <algorithm>
#include <map>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    double maxAmount(string initialCurrency, vector<vector<string>>& pairs1, vector<double>& rates1,
                     vector<vector<string>>& pairs2, vector<double>& rates2) {
        auto amountsFromStart = [&](vector<vector<string>>& pairs, vector<double>& rates) {
            map<string, vector<pair<string, double>>> graph;
            for (size_t i = 0; i < pairs.size(); i++) {
                graph[pairs[i][0]].push_back({pairs[i][1], rates[i]});
                graph[pairs[i][1]].push_back({pairs[i][0], 1.0 / rates[i]});
            }
            map<string, double> value;
            value[initialCurrency] = 1.0;
            vector<string> stack = {initialCurrency};
            while (!stack.empty()) {
                string cur = stack.back();
                stack.pop_back();
                for (auto& edge : graph[cur]) {
                    if (!value.count(edge.first)) {
                        value[edge.first] = value[cur] * edge.second;
                        stack.push_back(edge.first);
                    }
                }
            }
            return value;
        };
        map<string, double> day1 = amountsFromStart(pairs1, rates1);
        map<string, double> day2 = amountsFromStart(pairs2, rates2);
        double best = 1.0;
        for (auto& item : day1) {
            if (day2.count(item.first)) best = max(best, item.second / day2[item.first]);
        }
        return best;
    }
};

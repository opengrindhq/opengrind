#include <string>
#include <unordered_map>
#include <unordered_set>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<double> calcEquation(vector<vector<string>>& equations, vector<double>& values, vector<vector<string>>& queries) {
        unordered_map<string, vector<pair<string, double> > > graph;
        for (size_t i = 0; i < equations.size(); i++) {
            const string a = equations[i][0];
            const string b = equations[i][1];
            const double value = values[i];
            const double inverse = 1.0 / value;
            graph[a].push_back(make_pair(b, value));
            graph[b].push_back(make_pair(a, inverse));
        }
        vector<double> answers;
        for (size_t q = 0; q < queries.size(); q++) {
            const string start = queries[q][0];
            const string goal = queries[q][1];
            double answer = -1.0;
            if (graph.count(start)) {
                vector<pair<string, double> > stack;
                stack.push_back(make_pair(start, 1.0));
                unordered_set<string> seen;
                seen.insert(start);
                while (!stack.empty()) {
                    const string node = stack.back().first;
                    const double carried = stack.back().second;
                    stack.pop_back();
                    if (node == goal) {
                        answer = carried;
                        break;
                    }
                    const vector<pair<string, double> >& links = graph[node];
                    for (size_t e = 0; e < links.size(); e++) {
                        const string& nxt = links[e].first;
                        const double step = links[e].second;
                        const double product = carried * step;
                        if (!seen.count(nxt)) {
                            seen.insert(nxt);
                            stack.push_back(make_pair(nxt, product));
                        }
                    }
                }
            }
            answers.push_back(answer);
        }
        return answers;
    }
};

#include <map>
#include <set>
#include <string>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<double> calcEquation(vector<vector<string>>& equations, vector<double>& values, vector<vector<string>>& queries) {
        map<string, vector<pair<string, double> > > graph;
        for (size_t i = 0; i < equations.size(); i++) {
            const string a = equations[i][0];
            const string b = equations[i][1];
            graph[a].push_back(make_pair(b, values[i]));
            graph[b].push_back(make_pair(a, 1.0 / values[i]));
        }
        vector<double> answers;
        for (size_t q = 0; q < queries.size(); q++) {
            const string start = queries[q][0];
            const string goal = queries[q][1];
            double answer = -1.0;
            if (graph.count(start)) {
                vector<pair<string, double> > stack;
                stack.push_back(make_pair(start, 1.0));
                set<string> seen;
                seen.insert(start);
                while (!stack.empty()) {
                    pair<string, double> top = stack.back();
                    stack.pop_back();
                    if (top.first == goal) {
                        answer = top.second;
                        break;
                    }
                    const vector<pair<string, double> >& edges = graph[top.first];
                    for (size_t e = 0; e < edges.size(); e++) {
                        if (!seen.count(edges[e].first)) {
                            seen.insert(edges[e].first);
                            stack.push_back(make_pair(edges[e].first, top.second * edges[e].second));
                        }
                    }
                }
            }
            answers.push_back(answer);
        }
        return answers;
    }
};

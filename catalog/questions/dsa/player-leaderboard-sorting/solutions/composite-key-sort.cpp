#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> sortLeaderboard(vector<string>& names, vector<int>& scores) {
        vector<int> order(names.size());
        for (int i = 0; i < (int)order.size(); i++) order[i] = i;
        sort(order.begin(), order.end(), [&](int a, int b) {
            if (scores[a] != scores[b]) return scores[a] > scores[b];
            return names[a] < names[b];
        });
        vector<string> out;
        for (int i : order) out.push_back(names[i] + " " + to_string(scores[i]));
        return out;
    }
};

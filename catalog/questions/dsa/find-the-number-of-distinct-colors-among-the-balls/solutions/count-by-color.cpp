#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> queryResults(int limit, vector<vector<int>>& queries) {
        unordered_map<int, int> colorOf;       // ball -> the color it wears now
        unordered_map<int, int> ballsWearing;  // color -> how many balls wear it now
        vector<int> result;
        for (const auto& q : queries) {
            int ball = q[0], color = q[1];
            auto it = colorOf.find(ball);
            if (it != colorOf.end()) {
                int old = it->second;
                if (--ballsWearing[old] == 0) ballsWearing.erase(old);
            }
            colorOf[ball] = color;
            ballsWearing[color]++;
            result.push_back((int)ballsWearing.size());
        }
        return result;
    }
};

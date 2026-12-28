#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<bool> canMakePaliQueries(string s, vector<vector<int>>& queries) {
        vector<bool> answer;
        for (const vector<int>& query : queries) {
            int left = query[0], right = query[1], k = query[2];
            int counts[26] = {0};
            for (int i = left; i <= right; i++) counts[s[i] - 'a']++;
            int odd = 0;
            for (int count : counts) odd += count % 2;
            int changes = odd / 2;
            answer.push_back(changes <= k);
        }
        return answer;
    }
};

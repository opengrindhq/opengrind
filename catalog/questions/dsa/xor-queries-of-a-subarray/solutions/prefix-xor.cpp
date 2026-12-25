#include <vector>
using namespace std;

class Solution {
public:
    vector<int> xorQueries(vector<int>& arr, vector<vector<int>>& queries) {
        // prefix[i] is the XOR of the values before position i.
        vector<int> prefix(arr.size() + 1, 0);
        for (size_t i = 0; i < arr.size(); i++) {
            int upToHere = prefix[i] ^ arr[i];
            prefix[i + 1] = upToHere;
        }
        vector<int> answers;
        for (auto& query : queries) {
            int left = query[0], right = query[1];
            int upToRight = prefix[right + 1];
            int beforeLeft = prefix[left];
            answers.push_back(upToRight ^ beforeLeft);
        }
        return answers;
    }
};

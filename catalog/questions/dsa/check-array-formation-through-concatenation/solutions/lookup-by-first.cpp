#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    bool canFormArray(vector<int>& arr, vector<vector<int>>& pieces) {
        unordered_map<int, int> pieceAt;
        for (int k = 0; k < (int)pieces.size(); k++) {
            pieceAt[pieces[k][0]] = k;
        }
        size_t i = 0;
        while (i < arr.size()) {
            auto it = pieceAt.find(arr[i]);
            if (it == pieceAt.end()) return false;
            const vector<int>& piece = pieces[it->second];
            for (int v : piece) {
                if (i >= arr.size() || arr[i] != v) return false;
                i++;
            }
        }
        return true;
    }
};

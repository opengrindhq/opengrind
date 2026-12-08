#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int numberOfWeakCharacters(vector<vector<int>>& properties) {
        sort(properties.begin(), properties.end(), [](const vector<int>& p, const vector<int>& q) {
            return p[0] != q[0] ? p[0] < q[0] : p[1] > q[1];
        });
        int weak = 0, bestDefense = 0;
        for (int i = (int)properties.size() - 1; i >= 0; i--) {
            int defense = properties[i][1];
            if (defense < bestDefense) weak++;
            bestDefense = max(bestDefense, defense);
        }
        return weak;
    }
};

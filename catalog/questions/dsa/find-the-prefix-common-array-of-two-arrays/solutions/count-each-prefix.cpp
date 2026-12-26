#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> findThePrefixCommonArray(vector<int>& a, vector<int>& b) {
        int n = a.size();
        vector<int> result;
        for (int i = 0; i < n; i++) {
            unordered_set<int> firstA(a.begin(), a.begin() + i + 1);
            unordered_set<int> firstB(b.begin(), b.begin() + i + 1);
            unordered_set<int> shared;
            for (int value : firstA) {
                if (firstB.count(value)) shared.insert(value);
            }
            result.push_back(shared.size());
        }
        return result;
    }
};

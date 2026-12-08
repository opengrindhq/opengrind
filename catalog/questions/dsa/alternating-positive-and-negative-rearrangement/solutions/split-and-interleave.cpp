#include <vector>
using namespace std;

class Solution {
public:
    vector<int> rearrangeAlternating(vector<int>& arr) {
        vector<int> nonneg, neg;
        for (int x : arr) {
            if (x >= 0) nonneg.push_back(x);
            else neg.push_back(x);
        }
        vector<int> out;
        size_t i = 0;
        while (i < nonneg.size() && i < neg.size()) {
            out.push_back(nonneg[i]);
            out.push_back(neg[i]);
            i++;
        }
        for (size_t j = i; j < nonneg.size(); j++) out.push_back(nonneg[j]);
        for (size_t j = i; j < neg.size(); j++) out.push_back(neg[j]);
        return out;
    }
};

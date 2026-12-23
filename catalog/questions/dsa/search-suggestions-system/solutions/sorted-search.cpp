#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<string>> suggestedProducts(vector<string>& products, string searchWord) {
        vector<string>& ordered = products;
        sort(ordered.begin(), ordered.end());
        vector<vector<string>> answer;
        int size = ordered.size();
        for (size_t end = 1; end <= searchWord.size(); end++) {
            string prefix = searchWord.substr(0, end);
            int start = lowerBound(ordered, prefix);
            vector<string> found;
            int i = start;
            while (i < size && found.size() < 3 && ordered[i].compare(0, prefix.size(), prefix) == 0) {
                found.push_back(ordered[i]);
                i++;
            }
            answer.push_back(found);
        }
        return answer;
    }

private:
    int lowerBound(const vector<string>& items, const string& key) {
        int lo = 0, hi = items.size();
        while (lo < hi) {
            int mid = lo + (hi - lo) / 2;
            const string& value = items[mid];
            if (value < key) lo = mid + 1;  // mid and every name before it are smaller than key
            else hi = mid;  // mid and every name after it are not smaller
        }
        return lo;
    }
};

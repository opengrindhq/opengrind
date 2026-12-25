#include <algorithm>
#include <cstdlib>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> shortestToChar(string s, char c) {
        int n = (int)s.size();
        vector<int> places;
        for (int i = 0; i < n; i++) {
            if (s[i] == c) places.push_back(i);
        }
        vector<int> answer;
        vector<int> gaps(places.size());
        for (int i = 0; i < n; i++) {
            for (size_t k = 0; k < places.size(); k++) gaps[k] = abs(i - places[k]);
            int nearest = *min_element(gaps.begin(), gaps.end());
            answer.push_back(nearest);
        }
        return answer;
    }
};

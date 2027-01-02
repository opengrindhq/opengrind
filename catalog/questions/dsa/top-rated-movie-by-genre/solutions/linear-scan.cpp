#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string topRatedTitle(vector<string>& titles, vector<int>& ratings) {
        string bestTitle = titles[0];
        int bestRating = ratings[0];
        for (size_t i = 1; i < titles.size(); i++) {
            if (ratings[i] > bestRating || (ratings[i] == bestRating && titles[i] < bestTitle)) {
                bestTitle = titles[i];
                bestRating = ratings[i];
            }
        }
        return bestTitle;
    }
};

#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> deckRevealedIncreasing(vector<int>& deck) {
        int n = deck.size();
        vector<int> sortedDeck = deck;
        sort(sortedDeck.begin(), sortedDeck.end());
        vector<int> positions;
        for (int i = 0; i < n; i++) positions.push_back(i);
        vector<int> answer(n, 0);
        for (int value : sortedDeck) {
            // Taking the front of a list moves every later item one place forward.
            int position = positions.front();
            positions.erase(positions.begin());
            answer[position] = value;
            if (!positions.empty()) {
                int next = positions.front();
                positions.erase(positions.begin());
                positions.push_back(next);
            }
        }
        return answer;
    }
};

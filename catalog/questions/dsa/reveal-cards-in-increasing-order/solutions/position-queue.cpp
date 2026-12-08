#include <algorithm>
#include <deque>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> deckRevealedIncreasing(vector<int>& deck) {
        int n = deck.size();
        vector<int> sortedDeck = deck;
        sort(sortedDeck.begin(), sortedDeck.end());
        // The queue holds the positions in the order the reveal routine reaches them.
        deque<int> order;
        for (int i = 0; i < n; i++) order.push_back(i);
        vector<int> answer(n, 0);
        for (int value : sortedDeck) {
            answer[order.front()] = value;
            order.pop_front();
            if (!order.empty()) {
                order.push_back(order.front());
                order.pop_front();
            }
        }
        return answer;
    }
};

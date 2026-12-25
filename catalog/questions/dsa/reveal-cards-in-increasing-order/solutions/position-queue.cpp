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
        // The queue holds the positions still in the deck, top first.
        deque<int> queue;
        for (int i = 0; i < n; i++) queue.push_back(i);
        vector<int> answer(n, 0);
        for (int value : sortedDeck) {
            int position = queue.front();
            queue.pop_front();
            answer[position] = value;
            if (!queue.empty()) {
                queue.push_back(queue.front());
                queue.pop_front();
            }
        }
        return answer;
    }
};

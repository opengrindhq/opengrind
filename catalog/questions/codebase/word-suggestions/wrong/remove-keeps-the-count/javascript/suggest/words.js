'use strict';
// Which words the service takes, and how what people type is matched against them.
//
// Words come from the search box as people typed them. The service keeps one spelling of each, in
// lower case, so the box always shows the same word however it was first typed.

const MAX_LENGTH = 40;

const WORD = /^[A-Za-z0-9][A-Za-z0-9 -]*$/;
const TYPED = /^[A-Za-z0-9 -]*$/;

/** The word as the service keeps it, or null when text is not a word the service takes. */
function clean(text) {
    if (typeof text !== 'string' || text.length > MAX_LENGTH) return null;
    if (!WORD.test(text)) return null;
    return text.toLowerCase();
}

/** What has been typed so far, ready to compare with kept words, or null when nothing can match it. */
function cleanPrefix(text) {
    if (typeof text !== 'string' || text.length > MAX_LENGTH) return null;
    if (!TYPED.test(text)) return null;
    return text.toLowerCase();
}

/** The word cut to fit a column of the support console. */
function shorten(word, width) {
    if (word.length <= width) return word;
    return word.slice(0, width - 1) + '~';
}

module.exports = { MAX_LENGTH, clean, cleanPrefix, shorten };

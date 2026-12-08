/** Trimmed text, or null for none or only spaces. */
function blankToNull(text) {
  return text == null || !text.trim() ? null : text.trim();
}

module.exports = { blankToNull };

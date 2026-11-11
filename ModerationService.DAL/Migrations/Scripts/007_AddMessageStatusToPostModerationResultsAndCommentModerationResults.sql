alter table comment_moderation_results add column message_status int not null default 0;
alter table post_moderation_results add column message_status int not null default 0;